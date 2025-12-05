namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5674 =
    | Foo of Foo5673
    | Bar

[<RequireQualifiedAccess>]
module Foo5674 =
    let foo: Foo5674 = Foo5674.Foo Foo5673.foo

    let tryGetFoo (foo: Foo5674) : Foo5673 option =
        match foo with
        | Foo5674.Foo foo -> Some foo
        | Foo5674.Bar -> None
