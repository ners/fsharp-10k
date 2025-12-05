namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo726 =
    | Foo of Foo725
    | Bar

[<RequireQualifiedAccess>]
module Foo726 =
    let foo: Foo726 = Foo726.Foo Foo725.foo

    let tryGetFoo (foo: Foo726) : Foo725 option =
        match foo with
        | Foo726.Foo foo -> Some foo
        | Foo726.Bar -> None
