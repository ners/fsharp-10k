namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8734 =
    | Foo of Foo8733
    | Bar

[<RequireQualifiedAccess>]
module Foo8734 =
    let foo: Foo8734 = Foo8734.Foo Foo8733.foo

    let tryGetFoo (foo: Foo8734) : Foo8733 option =
        match foo with
        | Foo8734.Foo foo -> Some foo
        | Foo8734.Bar -> None
