namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9445 =
    | Foo of Foo9444
    | Bar

[<RequireQualifiedAccess>]
module Foo9445 =
    let foo: Foo9445 = Foo9445.Foo Foo9444.foo

    let tryGetFoo (foo: Foo9445) : Foo9444 option =
        match foo with
        | Foo9445.Foo foo -> Some foo
        | Foo9445.Bar -> None
