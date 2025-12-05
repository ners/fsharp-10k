namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9079 =
    | Foo of Foo9078
    | Bar

[<RequireQualifiedAccess>]
module Foo9079 =
    let foo: Foo9079 = Foo9079.Foo Foo9078.foo

    let tryGetFoo (foo: Foo9079) : Foo9078 option =
        match foo with
        | Foo9079.Foo foo -> Some foo
        | Foo9079.Bar -> None
