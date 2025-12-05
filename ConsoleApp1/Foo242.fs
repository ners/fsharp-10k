namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo242 =
    | Foo of Foo241
    | Bar

[<RequireQualifiedAccess>]
module Foo242 =
    let foo: Foo242 = Foo242.Foo Foo241.foo

    let tryGetFoo (foo: Foo242) : Foo241 option =
        match foo with
        | Foo242.Foo foo -> Some foo
        | Foo242.Bar -> None
