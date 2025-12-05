namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9103 =
    | Foo of Foo9102
    | Bar

[<RequireQualifiedAccess>]
module Foo9103 =
    let foo: Foo9103 = Foo9103.Foo Foo9102.foo

    let tryGetFoo (foo: Foo9103) : Foo9102 option =
        match foo with
        | Foo9103.Foo foo -> Some foo
        | Foo9103.Bar -> None
