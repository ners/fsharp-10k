namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3749 = Foo of Foo3748 | Bar

[<RequireQualifiedAccess>]
module Foo3749 =
    let foo: Foo3749 = Foo3749.Foo Foo3748.foo
