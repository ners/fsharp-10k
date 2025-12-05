namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9929 =
    | Foo of Foo9928
    | Bar

[<RequireQualifiedAccess>]
module Foo9929 =
    let foo: Foo9929 = Foo9929.Foo Foo9928.foo

    let tryGetFoo (foo: Foo9929) : Foo9928 option =
        match foo with
        | Foo9929.Foo foo -> Some foo
        | Foo9929.Bar -> None
