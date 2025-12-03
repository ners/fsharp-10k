namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3387 = Foo of Foo3386 | Bar

[<RequireQualifiedAccess>]
module Foo3387 =
    let foo: Foo3387 = Foo3387.Foo Foo3386.foo
