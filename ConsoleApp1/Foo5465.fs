namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5465 =
    | Foo of Foo5464
    | Bar

[<RequireQualifiedAccess>]
module Foo5465 =
    let foo: Foo5465 = Foo5465.Foo Foo5464.foo

    let tryGetFoo (foo: Foo5465) : Foo5464 option =
        match foo with
        | Foo5465.Foo foo -> Some foo
        | Foo5465.Bar -> None
