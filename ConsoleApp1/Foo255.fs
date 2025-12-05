namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo255 =
    | Foo of Foo254
    | Bar

[<RequireQualifiedAccess>]
module Foo255 =
    let foo: Foo255 = Foo255.Foo Foo254.foo

    let tryGetFoo (foo: Foo255) : Foo254 option =
        match foo with
        | Foo255.Foo foo -> Some foo
        | Foo255.Bar -> None
