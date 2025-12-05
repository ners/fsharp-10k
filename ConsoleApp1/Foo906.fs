namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo906 =
    | Foo of Foo905
    | Bar

[<RequireQualifiedAccess>]
module Foo906 =
    let foo: Foo906 = Foo906.Foo Foo905.foo

    let tryGetFoo (foo: Foo906) : Foo905 option =
        match foo with
        | Foo906.Foo foo -> Some foo
        | Foo906.Bar -> None
