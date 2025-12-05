namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8273 =
    | Foo of Foo8272
    | Bar

[<RequireQualifiedAccess>]
module Foo8273 =
    let foo: Foo8273 = Foo8273.Foo Foo8272.foo

    let tryGetFoo (foo: Foo8273) : Foo8272 option =
        match foo with
        | Foo8273.Foo foo -> Some foo
        | Foo8273.Bar -> None
