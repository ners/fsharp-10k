namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo929 =
    | Foo of Foo928
    | Bar

[<RequireQualifiedAccess>]
module Foo929 =
    let foo: Foo929 = Foo929.Foo Foo928.foo

    let tryGetFoo (foo: Foo929) : Foo928 option =
        match foo with
        | Foo929.Foo foo -> Some foo
        | Foo929.Bar -> None
