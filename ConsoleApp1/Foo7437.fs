namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7437 =
    | Foo of Foo7436
    | Bar

[<RequireQualifiedAccess>]
module Foo7437 =
    let foo: Foo7437 = Foo7437.Foo Foo7436.foo

    let tryGetFoo (foo: Foo7437) : Foo7436 option =
        match foo with
        | Foo7437.Foo foo -> Some foo
        | Foo7437.Bar -> None
