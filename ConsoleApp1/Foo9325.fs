namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9325 =
    | Foo of Foo9324
    | Bar

[<RequireQualifiedAccess>]
module Foo9325 =
    let foo: Foo9325 = Foo9325.Foo Foo9324.foo

    let tryGetFoo (foo: Foo9325) : Foo9324 option =
        match foo with
        | Foo9325.Foo foo -> Some foo
        | Foo9325.Bar -> None
