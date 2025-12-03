namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4799 = Foo of Foo4798 | Bar

[<RequireQualifiedAccess>]
module Foo4799 =
    let foo: Foo4799 = Foo4799.Foo Foo4798.foo
