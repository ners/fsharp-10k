namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4195 =
    | Foo of Foo4194
    | Bar

[<RequireQualifiedAccess>]
module Foo4195 =
    let foo: Foo4195 = Foo4195.Foo Foo4194.foo

    let tryGetFoo (foo: Foo4195) : Foo4194 option =
        match foo with
        | Foo4195.Foo foo -> Some foo
        | Foo4195.Bar -> None
