namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo737 =
    | Foo of Foo736
    | Bar

[<RequireQualifiedAccess>]
module Foo737 =
    let foo: Foo737 = Foo737.Foo Foo736.foo

    let tryGetFoo (foo: Foo737) : Foo736 option =
        match foo with
        | Foo737.Foo foo -> Some foo
        | Foo737.Bar -> None
