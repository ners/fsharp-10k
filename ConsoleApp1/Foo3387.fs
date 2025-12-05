namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3387 =
    | Foo of Foo3386
    | Bar

[<RequireQualifiedAccess>]
module Foo3387 =
    let foo: Foo3387 = Foo3387.Foo Foo3386.foo

    let tryGetFoo (foo: Foo3387) : Foo3386 option =
        match foo with
        | Foo3387.Foo foo -> Some foo
        | Foo3387.Bar -> None
