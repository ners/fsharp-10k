namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo214 =
    | Foo of Foo213
    | Bar

[<RequireQualifiedAccess>]
module Foo214 =
    let foo: Foo214 = Foo214.Foo Foo213.foo

    let tryGetFoo (foo: Foo214) : Foo213 option =
        match foo with
        | Foo214.Foo foo -> Some foo
        | Foo214.Bar -> None
