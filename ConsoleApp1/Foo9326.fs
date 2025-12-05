namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9326 =
    | Foo of Foo9325
    | Bar

[<RequireQualifiedAccess>]
module Foo9326 =
    let foo: Foo9326 = Foo9326.Foo Foo9325.foo

    let tryGetFoo (foo: Foo9326) : Foo9325 option =
        match foo with
        | Foo9326.Foo foo -> Some foo
        | Foo9326.Bar -> None
