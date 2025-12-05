namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4197 =
    | Foo of Foo4196
    | Bar

[<RequireQualifiedAccess>]
module Foo4197 =
    let foo: Foo4197 = Foo4197.Foo Foo4196.foo

    let tryGetFoo (foo: Foo4197) : Foo4196 option =
        match foo with
        | Foo4197.Foo foo -> Some foo
        | Foo4197.Bar -> None
