namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo305 =
    | Foo of Foo304
    | Bar

[<RequireQualifiedAccess>]
module Foo305 =
    let foo: Foo305 = Foo305.Foo Foo304.foo

    let tryGetFoo (foo: Foo305) : Foo304 option =
        match foo with
        | Foo305.Foo foo -> Some foo
        | Foo305.Bar -> None
