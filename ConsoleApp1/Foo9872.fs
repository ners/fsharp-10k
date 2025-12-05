namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9872 =
    | Foo of Foo9871
    | Bar

[<RequireQualifiedAccess>]
module Foo9872 =
    let foo: Foo9872 = Foo9872.Foo Foo9871.foo

    let tryGetFoo (foo: Foo9872) : Foo9871 option =
        match foo with
        | Foo9872.Foo foo -> Some foo
        | Foo9872.Bar -> None
