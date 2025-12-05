namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4835 =
    | Foo of Foo4834
    | Bar

[<RequireQualifiedAccess>]
module Foo4835 =
    let foo: Foo4835 = Foo4835.Foo Foo4834.foo

    let tryGetFoo (foo: Foo4835) : Foo4834 option =
        match foo with
        | Foo4835.Foo foo -> Some foo
        | Foo4835.Bar -> None
