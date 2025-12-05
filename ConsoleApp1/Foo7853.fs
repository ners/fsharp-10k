namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7853 =
    | Foo of Foo7852
    | Bar

[<RequireQualifiedAccess>]
module Foo7853 =
    let foo: Foo7853 = Foo7853.Foo Foo7852.foo

    let tryGetFoo (foo: Foo7853) : Foo7852 option =
        match foo with
        | Foo7853.Foo foo -> Some foo
        | Foo7853.Bar -> None
