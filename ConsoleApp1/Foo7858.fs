namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7858 =
    | Foo of Foo7857
    | Bar

[<RequireQualifiedAccess>]
module Foo7858 =
    let foo: Foo7858 = Foo7858.Foo Foo7857.foo

    let tryGetFoo (foo: Foo7858) : Foo7857 option =
        match foo with
        | Foo7858.Foo foo -> Some foo
        | Foo7858.Bar -> None
