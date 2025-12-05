namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4273 =
    | Foo of Foo4272
    | Bar

[<RequireQualifiedAccess>]
module Foo4273 =
    let foo: Foo4273 = Foo4273.Foo Foo4272.foo

    let tryGetFoo (foo: Foo4273) : Foo4272 option =
        match foo with
        | Foo4273.Foo foo -> Some foo
        | Foo4273.Bar -> None
