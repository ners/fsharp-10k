namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo930 =
    | Foo of Foo929
    | Bar

[<RequireQualifiedAccess>]
module Foo930 =
    let foo: Foo930 = Foo930.Foo Foo929.foo

    let tryGetFoo (foo: Foo930) : Foo929 option =
        match foo with
        | Foo930.Foo foo -> Some foo
        | Foo930.Bar -> None
