namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo789 =
    | Foo of Foo788
    | Bar

[<RequireQualifiedAccess>]
module Foo789 =
    let foo: Foo789 = Foo789.Foo Foo788.foo

    let tryGetFoo (foo: Foo789) : Foo788 option =
        match foo with
        | Foo789.Foo foo -> Some foo
        | Foo789.Bar -> None
