namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5673 =
    | Foo of Foo5672
    | Bar

[<RequireQualifiedAccess>]
module Foo5673 =
    let foo: Foo5673 = Foo5673.Foo Foo5672.foo

    let tryGetFoo (foo: Foo5673) : Foo5672 option =
        match foo with
        | Foo5673.Foo foo -> Some foo
        | Foo5673.Bar -> None
