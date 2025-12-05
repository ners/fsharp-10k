namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8735 =
    | Foo of Foo8734
    | Bar

[<RequireQualifiedAccess>]
module Foo8735 =
    let foo: Foo8735 = Foo8735.Foo Foo8734.foo

    let tryGetFoo (foo: Foo8735) : Foo8734 option =
        match foo with
        | Foo8735.Foo foo -> Some foo
        | Foo8735.Bar -> None
