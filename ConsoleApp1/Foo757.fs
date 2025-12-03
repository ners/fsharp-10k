namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo757 = Foo of Foo756 | Bar

[<RequireQualifiedAccess>]
module Foo757 =
    let foo: Foo757 = Foo757.Foo Foo756.foo
