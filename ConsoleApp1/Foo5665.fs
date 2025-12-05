namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5665 =
    | Foo of Foo5664
    | Bar

[<RequireQualifiedAccess>]
module Foo5665 =
    let foo: Foo5665 = Foo5665.Foo Foo5664.foo

    let tryGetFoo (foo: Foo5665) : Foo5664 option =
        match foo with
        | Foo5665.Foo foo -> Some foo
        | Foo5665.Bar -> None
