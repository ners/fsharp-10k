namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo308 =
    | Foo of Foo307
    | Bar

[<RequireQualifiedAccess>]
module Foo308 =
    let foo: Foo308 = Foo308.Foo Foo307.foo

    let tryGetFoo (foo: Foo308) : Foo307 option =
        match foo with
        | Foo308.Foo foo -> Some foo
        | Foo308.Bar -> None
