namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo276 =
    | Foo of Foo275
    | Bar

[<RequireQualifiedAccess>]
module Foo276 =
    let foo: Foo276 = Foo276.Foo Foo275.foo

    let tryGetFoo (foo: Foo276) : Foo275 option =
        match foo with
        | Foo276.Foo foo -> Some foo
        | Foo276.Bar -> None
