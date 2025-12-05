namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7479 =
    | Foo of Foo7478
    | Bar

[<RequireQualifiedAccess>]
module Foo7479 =
    let foo: Foo7479 = Foo7479.Foo Foo7478.foo

    let tryGetFoo (foo: Foo7479) : Foo7478 option =
        match foo with
        | Foo7479.Foo foo -> Some foo
        | Foo7479.Bar -> None
