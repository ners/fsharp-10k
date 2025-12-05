namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo905 =
    | Foo of Foo904
    | Bar

[<RequireQualifiedAccess>]
module Foo905 =
    let foo: Foo905 = Foo905.Foo Foo904.foo

    let tryGetFoo (foo: Foo905) : Foo904 option =
        match foo with
        | Foo905.Foo foo -> Some foo
        | Foo905.Bar -> None
