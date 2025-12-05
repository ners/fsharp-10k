namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo927 =
    | Foo of Foo926
    | Bar

[<RequireQualifiedAccess>]
module Foo927 =
    let foo: Foo927 = Foo927.Foo Foo926.foo

    let tryGetFoo (foo: Foo927) : Foo926 option =
        match foo with
        | Foo927.Foo foo -> Some foo
        | Foo927.Bar -> None
