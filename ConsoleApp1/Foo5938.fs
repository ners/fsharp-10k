namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5938 =
    | Foo of Foo5937
    | Bar

[<RequireQualifiedAccess>]
module Foo5938 =
    let foo: Foo5938 = Foo5938.Foo Foo5937.foo

    let tryGetFoo (foo: Foo5938) : Foo5937 option =
        match foo with
        | Foo5938.Foo foo -> Some foo
        | Foo5938.Bar -> None
