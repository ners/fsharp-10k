namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4094 =
    | Foo of Foo4093
    | Bar

[<RequireQualifiedAccess>]
module Foo4094 =
    let foo: Foo4094 = Foo4094.Foo Foo4093.foo

    let tryGetFoo (foo: Foo4094) : Foo4093 option =
        match foo with
        | Foo4094.Foo foo -> Some foo
        | Foo4094.Bar -> None
