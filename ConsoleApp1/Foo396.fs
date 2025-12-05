namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo396 =
    | Foo of Foo395
    | Bar

[<RequireQualifiedAccess>]
module Foo396 =
    let foo: Foo396 = Foo396.Foo Foo395.foo

    let tryGetFoo (foo: Foo396) : Foo395 option =
        match foo with
        | Foo396.Foo foo -> Some foo
        | Foo396.Bar -> None
