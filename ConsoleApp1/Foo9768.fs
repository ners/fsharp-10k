namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9768 =
    | Foo of Foo9767
    | Bar

[<RequireQualifiedAccess>]
module Foo9768 =
    let foo: Foo9768 = Foo9768.Foo Foo9767.foo

    let tryGetFoo (foo: Foo9768) : Foo9767 option =
        match foo with
        | Foo9768.Foo foo -> Some foo
        | Foo9768.Bar -> None
