namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5191 =
    | Foo of Foo5190
    | Bar

[<RequireQualifiedAccess>]
module Foo5191 =
    let foo: Foo5191 = Foo5191.Foo Foo5190.foo

    let tryGetFoo (foo: Foo5191) : Foo5190 option =
        match foo with
        | Foo5191.Foo foo -> Some foo
        | Foo5191.Bar -> None
