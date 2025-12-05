namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4138 =
    | Foo of Foo4137
    | Bar

[<RequireQualifiedAccess>]
module Foo4138 =
    let foo: Foo4138 = Foo4138.Foo Foo4137.foo

    let tryGetFoo (foo: Foo4138) : Foo4137 option =
        match foo with
        | Foo4138.Foo foo -> Some foo
        | Foo4138.Bar -> None
