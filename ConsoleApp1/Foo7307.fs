namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7307 =
    | Foo of Foo7306
    | Bar

[<RequireQualifiedAccess>]
module Foo7307 =
    let foo: Foo7307 = Foo7307.Foo Foo7306.foo

    let tryGetFoo (foo: Foo7307) : Foo7306 option =
        match foo with
        | Foo7307.Foo foo -> Some foo
        | Foo7307.Bar -> None
