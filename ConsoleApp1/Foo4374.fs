namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4374 =
    | Foo of Foo4373
    | Bar

[<RequireQualifiedAccess>]
module Foo4374 =
    let foo: Foo4374 = Foo4374.Foo Foo4373.foo

    let tryGetFoo (foo: Foo4374) : Foo4373 option =
        match foo with
        | Foo4374.Foo foo -> Some foo
        | Foo4374.Bar -> None
