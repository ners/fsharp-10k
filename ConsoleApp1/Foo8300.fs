namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8300 =
    | Foo of Foo8299
    | Bar

[<RequireQualifiedAccess>]
module Foo8300 =
    let foo: Foo8300 = Foo8300.Foo Foo8299.foo

    let tryGetFoo (foo: Foo8300) : Foo8299 option =
        match foo with
        | Foo8300.Foo foo -> Some foo
        | Foo8300.Bar -> None
