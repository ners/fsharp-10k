namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3604 = Foo of Foo3603 | Bar

[<RequireQualifiedAccess>]
module Foo3604 =
    let foo: Foo3604 = Foo3604.Foo Foo3603.foo
