namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo758 = Foo of Foo757 | Bar

[<RequireQualifiedAccess>]
module Foo758 =
    let foo: Foo758 = Foo758.Foo Foo757.foo
