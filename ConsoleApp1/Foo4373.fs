namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4373 =
    | Foo of Foo4372
    | Bar

[<RequireQualifiedAccess>]
module Foo4373 =
    let foo: Foo4373 = Foo4373.Foo Foo4372.foo

    let tryGetFoo (foo: Foo4373) : Foo4372 option =
        match foo with
        | Foo4373.Foo foo -> Some foo
        | Foo4373.Bar -> None
