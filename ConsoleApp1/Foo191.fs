namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo191 =
    | Foo of Foo190
    | Bar

[<RequireQualifiedAccess>]
module Foo191 =
    let foo: Foo191 = Foo191.Foo Foo190.foo

    let tryGetFoo (foo: Foo191) : Foo190 option =
        match foo with
        | Foo191.Foo foo -> Some foo
        | Foo191.Bar -> None
