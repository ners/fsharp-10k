namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9713 =
    | Foo of Foo9712
    | Bar

[<RequireQualifiedAccess>]
module Foo9713 =
    let foo: Foo9713 = Foo9713.Foo Foo9712.foo

    let tryGetFoo (foo: Foo9713) : Foo9712 option =
        match foo with
        | Foo9713.Foo foo -> Some foo
        | Foo9713.Bar -> None
