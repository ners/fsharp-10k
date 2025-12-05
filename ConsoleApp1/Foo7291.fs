namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7291 =
    | Foo of Foo7290
    | Bar

[<RequireQualifiedAccess>]
module Foo7291 =
    let foo: Foo7291 = Foo7291.Foo Foo7290.foo

    let tryGetFoo (foo: Foo7291) : Foo7290 option =
        match foo with
        | Foo7291.Foo foo -> Some foo
        | Foo7291.Bar -> None
