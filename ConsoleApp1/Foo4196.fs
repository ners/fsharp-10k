namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4196 =
    | Foo of Foo4195
    | Bar

[<RequireQualifiedAccess>]
module Foo4196 =
    let foo: Foo4196 = Foo4196.Foo Foo4195.foo

    let tryGetFoo (foo: Foo4196) : Foo4195 option =
        match foo with
        | Foo4196.Foo foo -> Some foo
        | Foo4196.Bar -> None
