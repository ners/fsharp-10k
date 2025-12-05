namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8795 =
    | Foo of Foo8794
    | Bar

[<RequireQualifiedAccess>]
module Foo8795 =
    let foo: Foo8795 = Foo8795.Foo Foo8794.foo

    let tryGetFoo (foo: Foo8795) : Foo8794 option =
        match foo with
        | Foo8795.Foo foo -> Some foo
        | Foo8795.Bar -> None
