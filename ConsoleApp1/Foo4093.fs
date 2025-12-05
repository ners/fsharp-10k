namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4093 =
    | Foo of Foo4092
    | Bar

[<RequireQualifiedAccess>]
module Foo4093 =
    let foo: Foo4093 = Foo4093.Foo Foo4092.foo

    let tryGetFoo (foo: Foo4093) : Foo4092 option =
        match foo with
        | Foo4093.Foo foo -> Some foo
        | Foo4093.Bar -> None
