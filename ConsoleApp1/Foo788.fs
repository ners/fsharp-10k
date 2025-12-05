namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo788 =
    | Foo of Foo787
    | Bar

[<RequireQualifiedAccess>]
module Foo788 =
    let foo: Foo788 = Foo788.Foo Foo787.foo

    let tryGetFoo (foo: Foo788) : Foo787 option =
        match foo with
        | Foo788.Foo foo -> Some foo
        | Foo788.Bar -> None
