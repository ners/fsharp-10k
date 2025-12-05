namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo393 =
    | Foo of Foo392
    | Bar

[<RequireQualifiedAccess>]
module Foo393 =
    let foo: Foo393 = Foo393.Foo Foo392.foo

    let tryGetFoo (foo: Foo393) : Foo392 option =
        match foo with
        | Foo393.Foo foo -> Some foo
        | Foo393.Bar -> None
