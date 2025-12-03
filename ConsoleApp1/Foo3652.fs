namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3652 = Foo of Foo3651 | Bar

[<RequireQualifiedAccess>]
module Foo3652 =
    let foo: Foo3652 = Foo3652.Foo Foo3651.foo
