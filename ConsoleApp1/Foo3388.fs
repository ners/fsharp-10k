namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3388 = Foo of Foo3387 | Bar

[<RequireQualifiedAccess>]
module Foo3388 =
    let foo: Foo3388 = Foo3388.Foo Foo3387.foo
